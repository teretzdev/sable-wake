namespace moveen.core {
    using System;
    using System.Collections.Generic;
    using moveen.descs;
    using moveen.utils;
    using UnityEngine;
    using UnityEngine.Serialization;

    [Serializable] public class Step2 {

        [NonSerialized] public Transform thisTransform;
        static int nextId;
        [NonSerialized][InstrumentalInfo] public int internalId = (nextId)++;
        [Tooltip("Put the foot closer on steep slopes")] public bool handleSteepSlopes = true;
        [Tooltip("Limit max step height (may lead to slippage)")] public bool limitMaxStepHeight;
        [Tooltip("Absolute max step height")] public float maxStepHeight = 0.5f;
        [Tooltip("Off: comfortPosRel will be same as the leg tip.\nOn: comfortPosRel can be defined separately from the leg tip.")] public bool detachedComfortPosRel;
        [Tooltip("Best (comfort) leg position")][FormerlySerializedAs("bestTargetRel")] public Vector3 comfortPosRel = new Vector3(0, -1, 0);
        [HideInInspector] public ISurfaceDetector surfaceDetector;
        [HideInInspector] public List<StepNeuro<Step2>> affectedByProgress = MUtil2.al<StepNeuro<Step2>>();
        [HideInInspector] public List<StepNeuro<Step2>> affectedByDeviation = MUtil2.al<StepNeuro<Step2>>();
        [HideInInspector] public List<StepNeuro<Step2>> affectedByDir = MUtil2.al<StepNeuro<Step2>>();
        [Header("Step dynamics (consider increasing of speeds if stepping is odd)")][Tooltip("Minimal leg stepping speed")] public float stepSpeedMin = 4;
        [Tooltip("Leg stepping speed X body speed dependency")] public float stepSpeedBodySpeedMul = 1.2f;
        [Tooltip("Leg stepping speed X body rotation speed dependency")] public float stepSpeedBodyRotSpeedMul = 4;
        public float maxAcceleration = 5;
        [Tooltip("Pause between leg decided to step, and it actually ups (0 for very light walk, 0.2 and more to add more weight)")] public float undockPause;
        [HideInInspector] public float airTime;
        [HideInInspector][InstrumentalInfo] public bool wasTooLong;
        [HideInInspector][InstrumentalInfo] public bool dockedState;
        [HideInInspector] public Vector3 bodyPos;
        [HideInInspector] public Quaternion bodyRot;
        [HideInInspector] public Quaternion projectedRot;
        [HideInInspector] public Vector3 bodySpeed;
        [HideInInspector] public Vector3 additionalDisplacement;
        [HideInInspector] public Vector3 terrainNormal = new Vector3(0, 1, 0);
        [HideInInspector] public float pursueBodySpeed = 1;
        [NonSerialized] public Vector3 bodyForward = new Vector3(1, 0, 0);
        [NonSerialized] public Vector3 bodyUp = new Vector3(0, 1, 0);
        [Header("Step geometry")][Tooltip("Show possible step trajectory")] public bool showTrajectory;
        [Tooltip("Step radius multiplier. Some leg layouts may require modification of default value")] public float comfortRadiusRatio = 1;
        [HideInInspector][InstrumentalInfo] public float comfortRadius;
        [Tooltip("Speed, with which foot is orienting in body's direction while in air")] public int footOrientationSpeed = 5;
        Quaternion possibleFootOrientation;
        [HideInInspector] public Quaternion footOrientation = Quaternion.identity;
        [FloatWarning(min=0)][Tooltip("Parameter for step trajectory, turn on 'showTrajectory' and look at changes")] public float targetDockR = 0.3f;
        [HideInInspector][InstrumentalInfo] public Vector3 targetTo;
        [FloatWarning(min=0)][Tooltip("Parameter for step trajectory, turn on 'showTrajectory' and look at changes")] public float undockInitialStrength = 3;
        [FloatWarning(min=0)][Tooltip("Parameter for step trajectory, turn on 'showTrajectory' and look at changes")] public float undockTime = 0.3f;
        [HideInInspector] public float undockHDif;
        public bool emergencyDown;
        [NonSerialized] public bool forbidHalf;
        [NonSerialized] public Vector3 forbidHalfPos;
        [NonSerialized] public Vector3 forbidHalfDir;
        [NonSerialized] public bool isExample;
        [HideInInspector][InstrumentalInfo] public bool switchToBottom;
        [HideInInspector][InstrumentalInfo] public bool wasUnderground;
        [HideInInspector][InstrumentalInfo] public Vector3 curTarget;
        [HideInInspector][InstrumentalInfo] public float speedSlow;
        [HideInInspector][InstrumentalInfo] public Vector3 calcTarget;
        [HideInInspector][InstrumentalInfo] public float legAlt;
        [HideInInspector][InstrumentalInfo] public float lastStepLen;
        [HideInInspector][InstrumentalInfo] public float lastDockedLen;
        [HideInInspector][InstrumentalInfo] public float lastAirLen;
        [HideInInspector][InstrumentalInfo] public float lastAirTime;
        [HideInInspector][InstrumentalInfo] public float lastLandTime;
        [HideInInspector][InstrumentalInfo] public Vector3 lastDockedAtLocal;
        [HideInInspector][InstrumentalInfo] public Vector3 lastUndockedAtLocal;
        [HideInInspector][InstrumentalInfo] public Vector3 basisAbs;
        [HideInInspector][InstrumentalInfo] public Vector3 acceleration;
        [HideInInspector][InstrumentalInfo] public float comfortFromSkel;
        [HideInInspector][InstrumentalInfo] public Vector3 bestTargetConservativeAbs = new Vector3(0, 0, 0);
        [HideInInspector][InstrumentalInfo] public Vector3 bestTargetConservativeUnprojAbs = new Vector3(0, 0, 0);
        [HideInInspector][InstrumentalInfo] public Vector3 bestTargetConservativeUnprojAbs2 = new Vector3(0, 0, 0);
        [HideInInspector][InstrumentalInfo] public Vector3 bestTargetProgressiveAbs = new Vector3(0, 0, 0);
        [HideInInspector][InstrumentalInfo] public Vector3 posAbs;
        [HideInInspector][InstrumentalInfo] public Vector3 wantedSpeed;
        [HideInInspector][InstrumentalInfo] public Vector3 speedAbs;
        [HideInInspector][InstrumentalInfo] public float undockPauseCur;
        [HideInInspector][InstrumentalInfo] public float undockUpLength;
        [HideInInspector][InstrumentalInfo] public Vector3 undockVec;
        [HideInInspector][InstrumentalInfo] public float undockProgress;
        [HideInInspector][InstrumentalInfo] public float undockCurTime;
        [HideInInspector][InstrumentalInfo] public float maxLen;
        [HideInInspector][InstrumentalInfo] public float fromAbove;
        [HideInInspector][InstrumentalInfo] public float landTime;
        [HideInInspector][InstrumentalInfo] public float deviation;
        [HideInInspector][InstrumentalInfo] public float progress;
        [HideInInspector][InstrumentalInfo] public float timedProgress;
        [HideInInspector][InstrumentalInfo] public float beFaster;
        [HideInInspector][InstrumentalInfo] public float legSpeed = 4;
        [HideInInspector][InstrumentalInfo] public Vector3 g = new Vector3(0, -9.81f, 0);
        [NonSerialized] public bool collectSteppingHistory;
        public CounterStacksCollection paramHistory = new CounterStacksCollection((10 * 50));

        public virtual void calcAbs(float dt, Vector3 futurePos, Quaternion futureRot) {
            bodyUp = bodyRot.rotate(Vector3.up);
            bodyForward = bodyRot.rotate(Vector3.right);
            Vector3 chosenTargetRel = comfortPosRel.add(additionalDisplacement);
            bestTargetConservativeUnprojAbs2 = toAbs(chosenTargetRel, bodyPos, projectedRot);
            bestTargetConservativeUnprojAbs = bestTargetConservativeUnprojAbs2.withSetY(bodyPos.y);
            bestTargetConservativeAbs = surfaceDetector.detect(bestTargetConservativeUnprojAbs, Vector3.up).limit(bestTargetConservativeUnprojAbs, (comfortRadius * 4));
            futurePos = futurePos.mix(futurePos.add(bodySpeed), 0.5f);
            if (emergencyDown)  {
                bestTargetProgressiveAbs = bestTargetConservativeAbs;
            } else  {
                 {
                    bestTargetProgressiveAbs = toAbs(chosenTargetRel, futurePos, projectedRot).withSetY(futurePos.y);
                    bestTargetProgressiveAbs = surfaceDetector.detect(bestTargetProgressiveAbs, Vector3.up);
                }
            }
            if (handleSteepSlopes)  {
                Vector3 downAbsPos = surfaceDetector.detect((basisAbs + (futurePos - bodyPos)), bodyUp);
                float fall = (bestTargetProgressiveAbs.y - downAbsPos.y);
                float mapped = MyMath.regionMapClamp(Math.Abs(fall), 0, (maxLen * 0.5f), 0, 1);
                bestTargetProgressiveAbs = bestTargetProgressiveAbs.mix(downAbsPos, mapped);
            }
            bestTargetProgressiveAbs = bestTargetProgressiveAbs.limit(bestTargetConservativeAbs, comfortRadius);
            if (forbidHalf)  {
                float x = bestTargetProgressiveAbs.sub(forbidHalfPos).scalarProduct(forbidHalfDir);
                if ((x < 0))  {
                    bestTargetProgressiveAbs = (bestTargetProgressiveAbs - ((x * 1.1f) * forbidHalfDir));
                }
            }
            if (limitMaxStepHeight)  {
                float cur = bestTargetProgressiveAbs.sub(basisAbs).y;
                if ((cur > maxStepHeight))  {
                    bestTargetProgressiveAbs = bestTargetProgressiveAbs.withSetY(-100500);
                }
            }
            comfortRadius = ((maxLen * 0.5f) * comfortRadiusRatio);
            deviationUnclamped = (MyMath.min(bestTargetConservativeAbs.dist(posAbs), bestTargetProgressiveAbs.dist(posAbs)) / comfortRadius);
            deviation = MyMath.clamp(deviationUnclamped, 0, 10);
        }

        [HideInInspector] public Vector3 oldPosAbs;
        [HideInInspector][InstrumentalInfo] public float airParam;
        [HideInInspector][InstrumentalInfo] public bool canGoAir;
        [HideInInspector][InstrumentalInfo] public Vector3 airTarget;
        float deviationUnclamped;
        [NonSerialized] P<Vector3> tmp = new P<Vector3>(new Vector3());
        public float cycleTime;
        public float curCycle;
        [NonSerialized] public bool prepare;

/*GENERATED*/        [Optimize]
/*GENERATED*/        public virtual void tick(float dt) {
/*GENERATED*/            curCycle = (curCycle + dt);
/*GENERATED*/            speedAbs.x = ((posAbs.x - oldPosAbs.x) / dt);
/*GENERATED*/            speedAbs.y = ((posAbs.y - oldPosAbs.y) / dt);
/*GENERATED*/            speedAbs.z = ((posAbs.z - oldPosAbs.z) / dt);
/*GENERATED*/            oldPosAbs = posAbs;
/*GENERATED*/            if ((this.comfortFromSkel > 0.99f))  {
/*GENERATED*/                if ((this.dockedState && (this.landTime > 0.2f)))  {
/*GENERATED*/                    if (this.collectSteppingHistory)  {
/*GENERATED*/                        this.paramHistory.stacks[this.paramHistory.current][HistoryInfoBean.beginStep] = 1;
/*GENERATED*/                    }
/*GENERATED*/                    if (this.dockedState)  {
/*GENERATED*/                        this.undockPauseCur = (this.undockPause * this.deviation);
/*GENERATED*/                    }
/*GENERATED*/                    this.switchToBottom = false;
/*GENERATED*/                    this.dockedState = false;
/*GENERATED*/                    this.undockProgress = 0;
/*GENERATED*/                    this.undockCurTime = 0;
/*GENERATED*/                    this.undockUpLength = (this.undockInitialStrength * this.undockHDif);
/*GENERATED*/                    this.targetTo = this.bestTargetProgressiveAbs;
/*GENERATED*/                    this.emergencyDown = false;
/*GENERATED*/                    this.lastUndockedAtLocal.x = (this.posAbs.x - this.bestTargetProgressiveAbs.x);
/*GENERATED*/                    this.lastUndockedAtLocal.y = (this.posAbs.y - this.bestTargetProgressiveAbs.y);
/*GENERATED*/                    this.lastUndockedAtLocal.z = (this.posAbs.z - this.bestTargetProgressiveAbs.z);
/*GENERATED*/                    float i_24 = (this.lastDockedAtLocal.x - this.lastUndockedAtLocal.x);
/*GENERATED*/                    float i_26 = (this.lastDockedAtLocal.y - this.lastUndockedAtLocal.y);
/*GENERATED*/                    float i_35 = (this.lastDockedAtLocal.z - this.lastUndockedAtLocal.z);
/*GENERATED*/                    double i_1 = Math.Sqrt(((i_24 * i_24) + (i_26 * i_26) + (i_35 * i_35)));
/*GENERATED*/                    this.lastStepLen = (float)(i_1);
/*GENERATED*/                    this.lastDockedLen = this.lastStepLen;
/*GENERATED*/                    this.lastLandTime = this.landTime;
/*GENERATED*/                }
/*GENERATED*/                this.wasTooLong = true;
/*GENERATED*/            } else  {
/*GENERATED*/                this.wasTooLong = false;
/*GENERATED*/            }
/*GENERATED*/            wantedSpeed = new Vector3();
/*GENERATED*/            airParam = 0;
/*GENERATED*/            if (!dockedState)  {
/*GENERATED*/                undockPauseCur = (undockPauseCur + dt);
/*GENERATED*/                landTime = 0;
/*GENERATED*/                if ((undockPauseCur >= undockPause))  {
/*GENERATED*/                    airTime = (airTime + dt);
/*GENERATED*/                    targetTo = bestTargetProgressiveAbs;
/*GENERATED*/                    this.undockCurTime = (this.undockCurTime + dt);
/*GENERATED*/                    this.undockProgress = (this.undockCurTime / this.undockTime);
/*GENERATED*/                    if ((this.undockProgress >= 1))  {
/*GENERATED*/                        this.undockProgress = 1;
/*GENERATED*/                        this.undockUpLength = 0;
/*GENERATED*/                        this.undockVec = new Vector3();
/*GENERATED*/                    } else  {
/*GENERATED*/                        this.undockUpLength = (((this.undockInitialStrength / this.legSpeed) * this.undockHDif) * (1 - this.undockProgress));
/*GENERATED*/                        this.undockVec.x = 0;
/*GENERATED*/                        this.undockVec.y = this.undockUpLength;
/*GENERATED*/                        this.undockVec.z = 0;
/*GENERATED*/                    }
/*GENERATED*/                    float i_62 = (this.basisAbs.x - this.posAbs.x);
/*GENERATED*/                    float i_63 = (this.basisAbs.y - this.posAbs.y);
/*GENERATED*/                    float i_64 = (this.basisAbs.z - this.posAbs.z);
/*GENERATED*/                    float i_27 = ((this.undockInitialStrength / 3) * (1 - this.undockProgress));
/*GENERATED*/                    float i_65 = 0;
/*GENERATED*/                    float i_66 = 0;
/*GENERATED*/                    float i_68 = 0;
/*GENERATED*/                    float i_41 = (float)(Math.Sqrt(((i_62 * i_62) + (i_63 * i_63) + (i_64 * i_64))));
/*GENERATED*/                    if ((i_41 > Vector3.kEpsilon))  {
/*GENERATED*/                        i_65 = (i_62 / i_41);
/*GENERATED*/                        i_66 = (i_63 / i_41);
/*GENERATED*/                        i_68 = (i_64 / i_41);
/*GENERATED*/                    } else  {
/*GENERATED*/                        i_65 = 0;
/*GENERATED*/                        i_66 = 0;
/*GENERATED*/                        i_68 = 0;
/*GENERATED*/                    }
/*GENERATED*/                    Vector3 i_33 = this.undockVec;
/*GENERATED*/                    this.undockVec.x = (i_33.x + (i_65 * i_27));
/*GENERATED*/                    this.undockVec.y = (i_33.y + (i_66 * i_27));
/*GENERATED*/                    this.undockVec.z = (i_33.z + (i_68 * i_27));
/*GENERATED*/                    float i_135 = (this.posAbs.x - this.targetTo.x);
/*GENERATED*/                    float i_138 = (this.posAbs.z - this.targetTo.z);
/*GENERATED*/                    float i_19 = (float)(Math.Sqrt(((i_135 * i_135) + (i_138 * i_138))));
/*GENERATED*/                    this.curTarget.x = this.targetTo.x;
/*GENERATED*/                    this.curTarget.y = (this.targetTo.y + this.targetDockR);
/*GENERATED*/                    this.curTarget.z = this.targetTo.z;
/*GENERATED*/                    if ((((i_19 > this.targetDockR) && !this.switchToBottom) || (this.undockProgress < 0.3f)))  {
/*GENERATED*/                    } else  {
/*GENERATED*/                        this.switchToBottom = true;
/*GENERATED*/                        this.curTarget.x = (this.targetTo.x - 0);
/*GENERATED*/                        this.curTarget.y = (this.targetTo.y - this.targetDockR);
/*GENERATED*/                        this.curTarget.z = (this.targetTo.z - 0);
/*GENERATED*/                    }
/*GENERATED*/                    float i_54 = (this.maxLen * 1.5f);
/*GENERATED*/                    float i_56 = (this.curTarget.x - this.basisAbs.x);
/*GENERATED*/                    float i_57 = (this.curTarget.y - this.basisAbs.y);
/*GENERATED*/                    float i_58 = (this.curTarget.z - this.basisAbs.z);
/*GENERATED*/                    float i_59 = (float)(Math.Sqrt(((i_56 * i_56) + (i_57 * i_57) + (i_58 * i_58))));
/*GENERATED*/                    float i_60 = 0;
/*GENERATED*/                    float i_61 = 0;
/*GENERATED*/                    float i_69 = 0;
/*GENERATED*/                    float i_15 = (float)(Math.Sqrt(((i_56 * i_56) + (i_57 * i_57) + (i_58 * i_58))));
/*GENERATED*/                    if ((i_15 > Vector3.kEpsilon))  {
/*GENERATED*/                        i_60 = (i_56 / i_15);
/*GENERATED*/                        i_61 = (i_57 / i_15);
/*GENERATED*/                        i_69 = (i_58 / i_15);
/*GENERATED*/                    } else  {
/*GENERATED*/                        i_60 = 0;
/*GENERATED*/                        i_61 = 0;
/*GENERATED*/                        i_69 = 0;
/*GENERATED*/                    }
/*GENERATED*/                    this.curTarget.x = ((((i_59 > i_54)) ? ((i_60 * i_54)) : (i_56)) + this.basisAbs.x);
/*GENERATED*/                    this.curTarget.y = ((((i_59 > i_54)) ? ((i_61 * i_54)) : (i_57)) + this.basisAbs.y);
/*GENERATED*/                    this.curTarget.z = ((((i_59 > i_54)) ? ((i_69 * i_54)) : (i_58)) + this.basisAbs.z);
/*GENERATED*/                    float i_55 = ((this.bestTargetConservativeUnprojAbs2.y - this.curTarget.y) / this.maxLen);
/*GENERATED*/                    float i_34 = (((i_55 < 1)) ? (i_55) : (1));
/*GENERATED*/                    this.airParam = ((this.canGoAir) ? ((((0 > i_34)) ? (0) : (i_34))) : (0));
/*GENERATED*/                    this.airTarget.x = (
/*GENERATED*/                        ((this.bestTargetConservativeUnprojAbs2.x - this.curTarget.x) * this.airParam) + 
/*GENERATED*/                        this.curTarget.x);
/*GENERATED*/                    this.airTarget.y = (
/*GENERATED*/                        ((this.bestTargetConservativeUnprojAbs2.y - this.curTarget.y) * this.airParam) + 
/*GENERATED*/                        this.curTarget.y);
/*GENERATED*/                    this.airTarget.z = (
/*GENERATED*/                        ((this.bestTargetConservativeUnprojAbs2.z - this.curTarget.z) * this.airParam) + 
/*GENERATED*/                        this.curTarget.z);
/*GENERATED*/                    float i_187 = (this.airTarget.x - this.posAbs.x);
/*GENERATED*/                    float i_188 = (this.airTarget.y - this.posAbs.y);
/*GENERATED*/                    float i_189 = (this.airTarget.z - this.posAbs.z);
/*GENERATED*/                    float i_21 = (float)(Math.Sqrt(((i_187 * i_187) + (i_188 * i_188) + (i_189 * i_189))));
/*GENERATED*/                    this.speedSlow = 1;
/*GENERATED*/                    if ((this.airParam > 0.1f))  {
/*GENERATED*/                        this.speedSlow = 0.1f;
/*GENERATED*/                    }
/*GENERATED*/                    float i_86 = ((((i_21 > 0.01f)) ? ((i_187 / i_21)) : (i_187)) + this.undockVec.x);
/*GENERATED*/                    float i_95 = ((((i_21 > 0.01f)) ? ((i_188 / i_21)) : (i_188)) + this.undockVec.y);
/*GENERATED*/                    float i_96 = ((((i_21 > 0.01f)) ? ((i_189 / i_21)) : (i_189)) + this.undockVec.z);
/*GENERATED*/                    float i_97 = 0;
/*GENERATED*/                    float i_98 = 0;
/*GENERATED*/                    float i_99 = 0;
/*GENERATED*/                    float i_112 = (float)(Math.Sqrt(((i_86 * i_86) + (i_95 * i_95) + (i_96 * i_96))));
/*GENERATED*/                    if ((i_112 > Vector3.kEpsilon))  {
/*GENERATED*/                        i_97 = (i_86 / i_112);
/*GENERATED*/                        i_98 = (i_95 / i_112);
/*GENERATED*/                        i_99 = (i_96 / i_112);
/*GENERATED*/                    } else  {
/*GENERATED*/                        i_97 = 0;
/*GENERATED*/                        i_98 = 0;
/*GENERATED*/                        i_99 = 0;
/*GENERATED*/                    }
/*GENERATED*/                    this.calcTarget.x = ((i_97 * this.legSpeed) * this.speedSlow);
/*GENERATED*/                    this.calcTarget.y = ((i_98 * this.legSpeed) * this.speedSlow);
/*GENERATED*/                    this.calcTarget.z = ((i_99 * this.legSpeed) * this.speedSlow);
/*GENERATED*/                    tmp.v = this.calcTarget;
/*GENERATED*/                    wantedSpeed = (wantedSpeed + tmp.v);
/*GENERATED*/                    if ((wantedSpeed.y < 0))  {
/*GENERATED*/                        undockCurTime = undockTime;
/*GENERATED*/                    }
/*GENERATED*/                    float i_25 = (float)(Math.Sqrt(((wantedSpeed.x * wantedSpeed.x) + (wantedSpeed.y * wantedSpeed.y) + (wantedSpeed.z * wantedSpeed.z))));
/*GENERATED*/                    float i_103 = 0;
/*GENERATED*/                    float i_104 = 0;
/*GENERATED*/                    float i_105 = 0;
/*GENERATED*/                    float i_120 = (float)(Math.Sqrt(((wantedSpeed.x * wantedSpeed.x) + (wantedSpeed.y * wantedSpeed.y) + (wantedSpeed.z * wantedSpeed.z))));
/*GENERATED*/                    if ((i_120 > Vector3.kEpsilon))  {
/*GENERATED*/                        i_103 = (wantedSpeed.x / i_120);
/*GENERATED*/                        i_104 = (wantedSpeed.y / i_120);
/*GENERATED*/                        i_105 = (wantedSpeed.z / i_120);
/*GENERATED*/                    } else  {
/*GENERATED*/                        i_103 = 0;
/*GENERATED*/                        i_104 = 0;
/*GENERATED*/                        i_105 = 0;
/*GENERATED*/                    }
/*GENERATED*/                    Vector3 i_87 = new Vector3((i_103 * legSpeed), (i_104 * legSpeed), (i_105 * legSpeed));
/*GENERATED*/                    wantedSpeed = (((i_25 > legSpeed)) ? (i_87) : (wantedSpeed));
/*GENERATED*/                    Vector3 i_28 = wantedSpeed;
/*GENERATED*/                    wantedSpeed.x = (i_28.x + (bodySpeed.x * pursueBodySpeed));
/*GENERATED*/                    wantedSpeed.y = (i_28.y + (bodySpeed.y * pursueBodySpeed));
/*GENERATED*/                    wantedSpeed.z = (i_28.z + (bodySpeed.z * pursueBodySpeed));
/*GENERATED*/                } else  {
/*GENERATED*/                }
/*GENERATED*/                Vector3 i_4 = new Vector3((wantedSpeed.x - speedAbs.x), (wantedSpeed.y - speedAbs.y), (wantedSpeed.z - speedAbs.z));
/*GENERATED*/                float i_216 = i_4.x;
/*GENERATED*/                float i_217 = i_4.y;
/*GENERATED*/                float i_218 = i_4.z;
/*GENERATED*/                float i_42 = (float)(Math.Sqrt(((i_216 * i_216) + (i_217 * i_217) + (i_218 * i_218))));
/*GENERATED*/                float i_117 = 0;
/*GENERATED*/                float i_118 = 0;
/*GENERATED*/                float i_119 = 0;
/*GENERATED*/                float i_213 = (float)(Math.Sqrt(((i_216 * i_216) + (i_217 * i_217) + (i_218 * i_218))));
/*GENERATED*/                if ((i_213 > Vector3.kEpsilon))  {
/*GENERATED*/                    i_117 = (i_4.x / i_213);
/*GENERATED*/                    i_118 = (i_4.y / i_213);
/*GENERATED*/                    i_119 = (i_4.z / i_213);
/*GENERATED*/                } else  {
/*GENERATED*/                    i_117 = 0;
/*GENERATED*/                    i_118 = 0;
/*GENERATED*/                    i_119 = 0;
/*GENERATED*/                }
/*GENERATED*/                Vector3 i_88 = new Vector3((i_117 * maxAcceleration), (i_118 * maxAcceleration), (i_119 * maxAcceleration));
/*GENERATED*/                acceleration = (((i_42 > maxAcceleration)) ? (i_88) : (i_4));
/*GENERATED*/            } else  {
/*GENERATED*/                airTime = 0;
/*GENERATED*/                undockPauseCur = 0;
/*GENERATED*/                landTime = (landTime + dt);
/*GENERATED*/                wantedSpeed = g;
/*GENERATED*/                acceleration.x = (wantedSpeed.x - speedAbs.x);
/*GENERATED*/                acceleration.y = (wantedSpeed.y - speedAbs.y);
/*GENERATED*/                acceleration.z = (wantedSpeed.z - speedAbs.z);
/*GENERATED*/            }
/*GENERATED*/            Vector3 i_45 = speedAbs;
/*GENERATED*/            speedAbs.x = (i_45.x + acceleration.x);
/*GENERATED*/            speedAbs.y = (i_45.y + acceleration.y);
/*GENERATED*/            speedAbs.z = (i_45.z + acceleration.z);
/*GENERATED*/            Vector3 i_49 = posAbs;
/*GENERATED*/            posAbs.x = (i_49.x + (speedAbs.x * dt));
/*GENERATED*/            posAbs.y = (i_49.y + (speedAbs.y * dt));
/*GENERATED*/            posAbs.z = (i_49.z + (speedAbs.z * dt));
/*GENERATED*/            if (isExample)  {
/*GENERATED*/                return ;
/*GENERATED*/            }
/*GENERATED*/            Vector3 i_6 = new Vector3(posAbs.x, (posAbs.y + maxLen), posAbs.z);
/*GENERATED*/            Vector3 curPosProjected = surfaceDetector.detect(i_6, new Vector3(0, 1, 0));
/*GENERATED*/            legAlt = (
/*GENERATED*/                (terrainNormal.x * (posAbs.x - curPosProjected.x)) + 
/*GENERATED*/                (terrainNormal.y * (posAbs.y - curPosProjected.y)) + 
/*GENERATED*/                (terrainNormal.z * (posAbs.z - curPosProjected.z)));
/*GENERATED*/            wasUnderground = false;
/*GENERATED*/            if ((legAlt < 0.01f))  {
/*GENERATED*/                wasUnderground = true;
/*GENERATED*/                posAbs = curPosProjected;
/*GENERATED*/            }
/*GENERATED*/            if (((legAlt < 0.01f) && switchToBottom))  {
/*GENERATED*/                if (!dockedState)  {
/*GENERATED*/                    lastDockedAtLocal.x = (posAbs.x - bestTargetConservativeAbs.x);
/*GENERATED*/                    lastDockedAtLocal.y = (posAbs.y - bestTargetConservativeAbs.y);
/*GENERATED*/                    lastDockedAtLocal.z = (posAbs.z - bestTargetConservativeAbs.z);
/*GENERATED*/                    float i_121 = (lastDockedAtLocal.x - lastUndockedAtLocal.x);
/*GENERATED*/                    float i_122 = (lastDockedAtLocal.y - lastUndockedAtLocal.y);
/*GENERATED*/                    float i_123 = (lastDockedAtLocal.z - lastUndockedAtLocal.z);
/*GENERATED*/                    double i_177 = Math.Sqrt(((i_121 * i_121) + (i_122 * i_122) + (i_123 * i_123)));
/*GENERATED*/                    lastStepLen = (float)(i_177);
/*GENERATED*/                    lastAirLen = lastStepLen;
/*GENERATED*/                    lastAirTime = airTime;
/*GENERATED*/                    cycleTime = ((cycleTime * 0.9f) + (curCycle * 0.1f));
/*GENERATED*/                    curCycle = 0;
/*GENERATED*/                }
/*GENERATED*/                dockedState = true;
/*GENERATED*/            }
/*GENERATED*/            float i_67 = (this.lastAirTime + this.lastLandTime);
/*GENERATED*/            if (this.dockedState)  {
/*GENERATED*/                this.timedProgress = (this.landTime / i_67);
/*GENERATED*/            } else  {
/*GENERATED*/                this.timedProgress = ((this.airTime + this.lastLandTime) / i_67);
/*GENERATED*/            }
/*GENERATED*/            bool i_89 = float.IsNaN(this.progress);
/*GENERATED*/            if (i_89)  {
/*GENERATED*/                this.progress = 0;
/*GENERATED*/            }
/*GENERATED*/            float i_178 = (((this.progress < 1)) ? (this.progress) : (1));
/*GENERATED*/            this.progress = (((0 > i_178)) ? (0) : (i_178));
/*GENERATED*/            if (this.collectSteppingHistory)  {
/*GENERATED*/                this.paramHistory.stacks[this.paramHistory.current][HistoryInfoBean.timedProgress] = this.timedProgress;
/*GENERATED*/            }
/*GENERATED*/            float i_131 = (this.curCycle / i_67);
/*GENERATED*/            float i_179 = (((i_131 < 1)) ? (i_131) : (1));
/*GENERATED*/            this.timedProgress = (((0 > i_179)) ? (0) : (i_179));
/*GENERATED*/            if ((!this.dockedState && (this.undockPauseCur > this.undockPause)))  {
/*GENERATED*/                this.surfaceDetector.detect(this.posAbs, new Vector3(0, 1, 0));
/*GENERATED*/                Quaternion i_92 = Quaternion.FromToRotation(new Vector3(0, 1, 0), this.surfaceDetector.normal);
/*GENERATED*/                float i_237 = i_92.x;
/*GENERATED*/                float i_238 = i_92.y;
/*GENERATED*/                float i_239 = i_92.z;
/*GENERATED*/                float i_240 = i_92.w;
/*GENERATED*/                this.possibleFootOrientation.x = (
/*GENERATED*/                    ((i_240 * this.projectedRot.x) + (i_237 * this.projectedRot.w) + (i_238 * this.projectedRot.z)) - 
/*GENERATED*/                    (i_239 * this.projectedRot.y));
/*GENERATED*/                this.possibleFootOrientation.y = (
/*GENERATED*/                    ((i_240 * this.projectedRot.y) + (i_238 * this.projectedRot.w) + (i_239 * this.projectedRot.x)) - 
/*GENERATED*/                    (i_237 * this.projectedRot.z));
/*GENERATED*/                this.possibleFootOrientation.z = (
/*GENERATED*/                    ((i_240 * this.projectedRot.z) + (i_239 * this.projectedRot.w) + (i_237 * this.projectedRot.y)) - 
/*GENERATED*/                    (i_238 * this.projectedRot.x));
/*GENERATED*/                this.possibleFootOrientation.w = (
/*GENERATED*/                    (((i_240 * this.projectedRot.w) - (i_237 * this.projectedRot.x)) - (i_238 * this.projectedRot.y)) - 
/*GENERATED*/                    (i_239 * this.projectedRot.z));
/*GENERATED*/                float i_136 = (dt * this.footOrientationSpeed);
/*GENERATED*/                float i_180 = (((i_136 < 1)) ? (i_136) : (1));
/*GENERATED*/                this.footOrientation = Quaternion.Lerp(this.footOrientation, this.possibleFootOrientation, (((0 > i_180)) ? (0) : (i_180)));
/*GENERATED*/            }
/*GENERATED*/            if (this.collectSteppingHistory)  {
/*GENERATED*/                this.paramHistory.stacks[this.paramHistory.current][HistoryInfoBean.deviation] = this.deviation;
/*GENERATED*/                float i_94 = ((((this.progress > 0.5f)) ? ((1 - this.progress)) : (this.progress)) * 2);
/*GENERATED*/                this.paramHistory.stacks[this.paramHistory.current][HistoryInfoBean.progress] = ((this.dockedState) ? (i_94) : (-i_94));
/*GENERATED*/                this.paramHistory.stacks[this.paramHistory.current][HistoryInfoBean.land] = ((this.dockedState) ? (1) : (0));
/*GENERATED*/                this.paramHistory.stacks[this.paramHistory.current][HistoryInfoBean.switchToBottom] = ((this.switchToBottom) ? (1) : (0));
/*GENERATED*/                this.paramHistory.stacks[this.paramHistory.current][HistoryInfoBean.legAlt] = (this.legAlt * 3);
/*GENERATED*/                this.paramHistory.stacks[this.paramHistory.current][HistoryInfoBean.wasTooLong] = ((this.wasTooLong) ? (1) : (0));
/*GENERATED*/                this.paramHistory.stacks[this.paramHistory.current][HistoryInfoBean.undockProgress] = this.undockProgress;
/*GENERATED*/            }
/*GENERATED*/        }
        void history() {
            if (collectSteppingHistory)  {
                paramHistory.setValue(HistoryInfoBean.deviation, deviation);
                float p = (((progress > 0.5f)) ? ((1 - progress)) : (progress));
                p = (p * 2);
                paramHistory.setValue(HistoryInfoBean.progress, ((dockedState) ? (p) : (-p)));
                paramHistory.setValue(HistoryInfoBean.land, ((dockedState) ? (1) : (0)));
                paramHistory.setValue(HistoryInfoBean.switchToBottom, ((switchToBottom) ? (1) : (0)));
                paramHistory.setValue(HistoryInfoBean.legAlt, (legAlt * 3));
                paramHistory.setValue(HistoryInfoBean.wasTooLong, ((wasTooLong) ? (1) : (0)));
                paramHistory.setValue(HistoryInfoBean.undockProgress, undockProgress);
            }
        }
        void tickProgress() {
            float wholeCycle = (lastAirTime + lastLandTime);
            if (dockedState)  {
                timedProgress = (landTime / wholeCycle);
            } else  {
                 {
                    timedProgress = ((airTime + lastLandTime) / wholeCycle);
                }
            }
            if (float.IsNaN(progress))  {
                progress = 0;
            }
            progress = MyMath.clamp(progress, 0, 1);
            if (collectSteppingHistory)  {
                paramHistory.setValue(HistoryInfoBean.timedProgress, timedProgress);
            }
            timedProgress = MyMath.clamp((curCycle / wholeCycle), 0, 1);
        }
/*GENERATED*/        [Optimize]
/*GENERATED*/        public virtual void tickFoot(float dt) {
/*GENERATED*/            if ((!dockedState && (undockPauseCur > undockPause)))  {
/*GENERATED*/                surfaceDetector.detect(posAbs, new Vector3(0, 1, 0));
/*GENERATED*/                Quaternion i_3 = Quaternion.FromToRotation(new Vector3(0, 1, 0), surfaceDetector.normal);
/*GENERATED*/                float i_12 = i_3.x;
/*GENERATED*/                float i_14 = i_3.y;
/*GENERATED*/                float i_15 = i_3.z;
/*GENERATED*/                float i_16 = i_3.w;
/*GENERATED*/                possibleFootOrientation.x = (
/*GENERATED*/                    ((i_16 * projectedRot.x) + (i_12 * projectedRot.w) + (i_14 * projectedRot.z)) - 
/*GENERATED*/                    (i_15 * projectedRot.y));
/*GENERATED*/                possibleFootOrientation.y = (
/*GENERATED*/                    ((i_16 * projectedRot.y) + (i_14 * projectedRot.w) + (i_15 * projectedRot.x)) - 
/*GENERATED*/                    (i_12 * projectedRot.z));
/*GENERATED*/                possibleFootOrientation.z = (
/*GENERATED*/                    ((i_16 * projectedRot.z) + (i_15 * projectedRot.w) + (i_12 * projectedRot.y)) - 
/*GENERATED*/                    (i_14 * projectedRot.x));
/*GENERATED*/                possibleFootOrientation.w = (
/*GENERATED*/                    (((i_16 * projectedRot.w) - (i_12 * projectedRot.x)) - (i_14 * projectedRot.y)) - 
/*GENERATED*/                    (i_15 * projectedRot.z));
/*GENERATED*/                float i_7 = (dt * footOrientationSpeed);
/*GENERATED*/                float i_13 = (((i_7 < 1)) ? (i_7) : (1));
/*GENERATED*/                footOrientation = Quaternion.Lerp(footOrientation, possibleFootOrientation, (((0 > i_13)) ? (0) : (i_13)));
/*GENERATED*/            }
/*GENERATED*/        }
        public virtual void checkTooLong() {
            if ((comfortFromSkel > 0.99f))  {
                if ((dockedState && (landTime > 0.2f)))  {
                    beginStep(1);
                }
                wasTooLong = true;
            } else  {
                 {
                    wasTooLong = false;
                }
            }
        }
        public virtual void beginStep(float undockStrength) {
            if (collectSteppingHistory)  {
                paramHistory.setValue(HistoryInfoBean.beginStep, 1);
            }
            if (dockedState)  {
                undockPauseCur = (undockPause * (1 - undockStrength));
                undockPauseCur = MyMath.mix(undockPauseCur, undockPause, deviation);
            }
            if ((undockStrength > 0))  {
                switchToBottom = false;
            }
            dockedState = false;
            undockProgress = (1 - undockStrength);
            undockCurTime = (undockProgress * undockTime);
            undockUpLength = MyMath.mix((undockInitialStrength * undockHDif), 0, undockProgress);
            targetTo = bestTargetProgressiveAbs;
            emergencyDown = false;
            lastUndockedAtLocal = posAbs.sub(bestTargetProgressiveAbs);
            lastStepLen = lastDockedAtLocal.dist(lastUndockedAtLocal);
            lastDockedLen = lastStepLen;
            lastLandTime = landTime;
        }
        public virtual void reset(Vector3 pos, Quaternion rot) {
            MUtil.logEvent(this, ("reset " + pos));
            comfortRadius = ((maxLen * 0.5f) * comfortRadiusRatio);
            bodyPos = pos;
            bodyRot = rot;
            bestTargetConservativeUnprojAbs = (toAbs(comfortPosRel, bodyPos, rot) + additionalDisplacement);
            bestTargetConservativeAbs = bestTargetConservativeUnprojAbs;
            bestTargetProgressiveAbs = bestTargetConservativeUnprojAbs;
            posAbs = bestTargetConservativeUnprojAbs;
            oldPosAbs = bestTargetConservativeUnprojAbs;
            speedAbs = new Vector3();
            acceleration = new Vector3();
            undockPauseCur = 0;
            airTime = 0;
            undockProgress = 100500;
            undockCurTime = 100500;
            footOrientation = rot;
            lastDockedAtLocal = comfortPosRel;
            lastUndockedAtLocal = comfortPosRel;
        }
        public static Vector3 toAbs(Vector3 abs, Vector3 pos, Quaternion rot) {
            return rot.rotate(abs).add(pos);
        }
        public virtual void targetFill(P<Vector3> pvec) {
            Vector3 from = posAbs;
            float fromToDist = from.sub(targetTo).withSetY(0).length();
            curTarget = targetTo.add(0, targetDockR, 0);
            if ((((fromToDist > targetDockR) && !switchToBottom) || (undockProgress < 0.3f)))  {
            } else  {
                 {
                    switchToBottom = true;
                    curTarget = targetTo.sub(0, targetDockR, 0);
                }
            }
            curTarget = curTarget.limit(basisAbs, (maxLen * 1.5f));
            airParam = ((canGoAir) ? (MyMath.clamp(((bestTargetConservativeUnprojAbs2.y - curTarget.y) / maxLen), 0, 1)) : (0));
            airTarget = curTarget.mix(bestTargetConservativeUnprojAbs2, airParam);
            Vector3 pos2target = airTarget.sub(posAbs);
            float posTargetLen = pos2target.length();
            Vector3 dir = (((posTargetLen > 0.01f)) ? ((pos2target / posTargetLen)) : (pos2target));
            speedSlow = 1;
            if ((airParam > 0.1f))  {
                speedSlow = 0.1f;
            }
            calcTarget = (dir.add(undockVec).normalized(legSpeed) * speedSlow);
            pvec.v = calcTarget;
        }
        public virtual void undockTick(float dt) {
            undockCurTime += dt;
            undockProgress = (undockCurTime / undockTime);
            if ((undockProgress >= 1))  {
                undockProgress = 1;
                undockUpLength = 0;
                undockVec = new Vector3();
            } else  {
                 {
                    undockUpLength = MyMath.mix(((undockInitialStrength / legSpeed) * undockHDif), 0, undockProgress);
                    undockVec = new Vector3(0, undockUpLength, 0);
                }
            }
            undockVec += (basisAbs - posAbs).normalized(((undockInitialStrength / 3) * (1 - undockProgress)));
        }

    }
}

